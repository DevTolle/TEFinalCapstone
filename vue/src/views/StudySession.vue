<template>
  <div class="main">
    <div class="card-primary">
      <div class="header">
        <p>Question: {{ currentCard + 1 }}</p>
        <p>{{ $store.state.DeckOfCards[currentCard].question }}</p>
      </div>
      <div class="buttons">
        <button id="correct" v-on:click="markCorrect()">Correct</button>
        <button id="wrong" v-on:click="markIncorrect()">Incorrect</button>
      </div>
    </div>
    <div>
      <button v-on:click="completeSession()">Complete Session</button>
    </div>
  </div>
</template>

<script>
export default {
<<<<<<< HEAD
  data() {
    return {
      currentCard: 0,
    };
  },
  methods: {
    nextCard() {
      if (this.currentCard < this.$store.state.DeckOfCards.length - 1) {
        this.currentCard++;
      } else {
        this.$router.push({ name: "result" });
      }
=======
    data(){
        return{
            currentCard: 0,
        };
>>>>>>> 687c2af93db2a647582d2655199d9eb331537b35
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
};
</script>

<style scoped>
.card {
    display: grid;
    grid-template-areas: 
    "top top top"
    "question question question"
    "correct middle wrong"
}
.header {
  display: grid;
  grid-area: top;
  font-weight: bold;
  text-align: center;
}
#correct {
    background-color: green;
    grid-area: correct;
}
#wrong {
    grid-area: wrong;
    background-color: red;
}
</style>