<template>
  <div class="main">
<<<<<<< HEAD
    <div class="flash-card-div" v-bind:style="backGround">
=======
    <!--<div class="card-primary">
      <div class="header">
        <p>{{ currentCard + 1 }}</p>
        <div class="question" v-show="!isFlipped">
          <p>{{ $store.state.DeckOfCards[currentCard].question }}</p>
          <button
            type="button"
            class="btn"
            id="flip"
            v-on:click="isFlipped = !isFlipped"
          >
            Flip
          </button>
        </div>
        <div class="answer" v-show="isFlipped">
          <p>{{ $store.state.DeckOfCards[currentCard].answer }}</p>
          <div class="buttons">
            <button id="correct" v-on:click="markCorrect()">Correct</button>
            <button id="wrong" v-on:click="markIncorrect()">Incorrect</button>
          </div>
        </div>
      </div>
    </div>
    <div>
      <button v-on:click="completeSession()">Complete Session</button>
    </div>-->
    <div class="flash-card-div" v-bind:style="background">
>>>>>>> 83de03bad44608f659351e8fa8d161c0db40169e
      <div id="front" v-if="!isFlipped">
        <div class="top-of-card">
          <p id="card-label">
            Question {{ currentCard + 1 }} of
            {{ $store.state.DeckOfCards.length }}
          </p>
          <div id="button-div">
            <button
              type="button"
              class="btn"
              id="flip"
              v-on:click="isFlipped = !isFlipped"
            >
              Flip
            </button>
          </div>
        </div>
        <p id="question">
          {{ $store.state.DeckOfCards[currentCard].question }}
        </p>
      </div>
      <div id="back" v-if="isFlipped">
<<<<<<< HEAD
=======
        <div class="top-of-card">
          <button id="correct" v-on:click="markCorrect()">Correct</button>
          <button id="wrong" v-on:click="markIncorrect()">Incorrect</button>
        </div>
>>>>>>> 83de03bad44608f659351e8fa8d161c0db40169e
        <p id="answer">{{ $store.state.DeckOfCards[currentCard].answer }}</p>
        <div class="bottom-of-card">
          <button id="correct" v-on:click="markCorrect()"><i class="fa-solid fa-circle-check fa-4x"></i></button>
          <button id="wrong" v-on:click="markIncorrect()"><i class="fa-solid fa-circle-xmark fa-4x"></i></button>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  data() {
    return {
      currentCard: 0,
      isFlipped: false,
    };
  },
  methods: {
    nextCard() {
      if (this.currentCard < this.$store.state.DeckOfCards.length - 1) {
        this.currentCard++;
        this.isFlipped = false;
      } else {
        this.$router.push({ name: "result" });
      }
    },

    previousCard() {
      if (this.currentCard > 0) {
        this.currentCard--;
      }
    },

    completeSession() {
      this.$router.push({ name: "result" });
    },

    markCorrect() {
      this.$store.commit("QUESTION_ANSWERED", true);
      this.nextCard();
    },

    markIncorrect() {
      this.$store.commit("QUESTION_ANSWERED", false);
      this.nextCard();
    },
  },
  computed: {
    background() {
      if (this.isFlipped == true) {
        return;
      }
      return {
        backgroundImage: `url(${require("../../public/index-card-resized.jpg")})`,
      };
    },
  },
};
</script>

<style scoped>
#question {
  border: 0px;
  font-size: 28px;
  margin-top: 20px;
}

#answer {
  border: 0px;
  font-size: 28px;
  font-weight: bold;
  margin-top: 50px;
}

.top-of-card {
  display: flex;
  justify-content: space-between;
}
.bottom-of-card {
  display: flex;
  justify-content: center;
  text-align: center;
  padding: 20px 20px 20px 20px;
}

#card-label {
  font-size: 50px;
  border: 0px;
}

.flash-card-div {
  width: 600px;
  height: 360px;
  margin-top: 40px;
  background-color: white;
}

.main {
  display: flex;
  justify-content: center;
}
.header {
  display: grid;
  grid-area: top;
  font-weight: bold;
  text-align: center;
}
#correct {
  display: flex;
  margin-right: 50px;
  border: none;
  background: white;
  color: green;
  margin-top: 100px;
}
#wrong {
  display: flex;
  border: none;
  background: white;
  color: red;
  margin-top: 100px;
}
</style>