<template>
  <div class="main">
    <div class="flash-card-div" v-bind:style="background">
      <div id="front" v-if="!isFlipped">
        <div class="top-of-card">
          <p id="card-label">
            Question {{ currentCard + 1 }} of
            {{ $store.state.DeckOfCards.length }}
          </p>
          <div id="button-div">
            <button
              type="button"
              class="btn card-btn"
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
        <div class="answer-container">
          <p id="answer">{{ $store.state.DeckOfCards[currentCard].answer }}</p>
        </div>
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
  margin-top: 0px;
  height: fit-content;
  overflow-wrap: break-word;
}

#answer {
  border: 0px;
  font-size: 28px;
  font-weight: bold;
  margin-top: 50px;
  flex-wrap: wrap;
  height: fit-content;
  overflow-wrap: break-word;
}

#card-label {
  font-size: 50px;
  border: 0px;
  padding-left:16px;
  margin-bottom: 0px;
}

.top-of-card {
  display: flex;
  justify-content: space-between;
}

.answer-container{
  height: 220px;
}

.bottom-of-card {
  display: flex;
  justify-content: center;
  text-align: center;
  padding: 20px 20px 20px 20px;
  height: 76px;
  position:sticky;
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
  margin-right: 50px;
  border: none;
  background: white;
  color: green;
}

#wrong {
  border: none;
  background: white;
  color: red;
}

#back {
  text-align: center;
}

#question{
  padding-left: 16px;
}
</style>